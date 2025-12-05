namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9649 =
    | Foo of Foo9648
    | Bar

[<RequireQualifiedAccess>]
module Foo9649 =
    let foo: Foo9649 = Foo9649.Foo Foo9648.foo

    let tryGetFoo (foo: Foo9649) : Foo9648 option =
        match foo with
        | Foo9649.Foo foo -> Some foo
        | Foo9649.Bar -> None
