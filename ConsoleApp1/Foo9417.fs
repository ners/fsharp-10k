namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9417 =
    | Foo of Foo9416
    | Bar

[<RequireQualifiedAccess>]
module Foo9417 =
    let foo: Foo9417 = Foo9417.Foo Foo9416.foo

    let tryGetFoo (foo: Foo9417) : Foo9416 option =
        match foo with
        | Foo9417.Foo foo -> Some foo
        | Foo9417.Bar -> None
