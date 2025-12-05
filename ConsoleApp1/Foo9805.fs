namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9805 =
    | Foo of Foo9804
    | Bar

[<RequireQualifiedAccess>]
module Foo9805 =
    let foo: Foo9805 = Foo9805.Foo Foo9804.foo

    let tryGetFoo (foo: Foo9805) : Foo9804 option =
        match foo with
        | Foo9805.Foo foo -> Some foo
        | Foo9805.Bar -> None
