namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8974 =
    | Foo of Foo8973
    | Bar

[<RequireQualifiedAccess>]
module Foo8974 =
    let foo: Foo8974 = Foo8974.Foo Foo8973.foo

    let tryGetFoo (foo: Foo8974) : Foo8973 option =
        match foo with
        | Foo8974.Foo foo -> Some foo
        | Foo8974.Bar -> None
