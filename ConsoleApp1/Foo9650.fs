namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9650 =
    | Foo of Foo9649
    | Bar

[<RequireQualifiedAccess>]
module Foo9650 =
    let foo: Foo9650 = Foo9650.Foo Foo9649.foo

    let tryGetFoo (foo: Foo9650) : Foo9649 option =
        match foo with
        | Foo9650.Foo foo -> Some foo
        | Foo9650.Bar -> None
