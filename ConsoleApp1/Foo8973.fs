namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8973 =
    | Foo of Foo8972
    | Bar

[<RequireQualifiedAccess>]
module Foo8973 =
    let foo: Foo8973 = Foo8973.Foo Foo8972.foo

    let tryGetFoo (foo: Foo8973) : Foo8972 option =
        match foo with
        | Foo8973.Foo foo -> Some foo
        | Foo8973.Bar -> None
