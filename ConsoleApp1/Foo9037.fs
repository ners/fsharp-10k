namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9037 =
    | Foo of Foo9036
    | Bar

[<RequireQualifiedAccess>]
module Foo9037 =
    let foo: Foo9037 = Foo9037.Foo Foo9036.foo

    let tryGetFoo (foo: Foo9037) : Foo9036 option =
        match foo with
        | Foo9037.Foo foo -> Some foo
        | Foo9037.Bar -> None
