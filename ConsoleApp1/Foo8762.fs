namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8762 =
    | Foo of Foo8761
    | Bar

[<RequireQualifiedAccess>]
module Foo8762 =
    let foo: Foo8762 = Foo8762.Foo Foo8761.foo

    let tryGetFoo (foo: Foo8762) : Foo8761 option =
        match foo with
        | Foo8762.Foo foo -> Some foo
        | Foo8762.Bar -> None
