namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9869 =
    | Foo of Foo9868
    | Bar

[<RequireQualifiedAccess>]
module Foo9869 =
    let foo: Foo9869 = Foo9869.Foo Foo9868.foo

    let tryGetFoo (foo: Foo9869) : Foo9868 option =
        match foo with
        | Foo9869.Foo foo -> Some foo
        | Foo9869.Bar -> None
