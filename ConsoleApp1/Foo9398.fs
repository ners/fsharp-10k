namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9398 =
    | Foo of Foo9397
    | Bar

[<RequireQualifiedAccess>]
module Foo9398 =
    let foo: Foo9398 = Foo9398.Foo Foo9397.foo

    let tryGetFoo (foo: Foo9398) : Foo9397 option =
        match foo with
        | Foo9398.Foo foo -> Some foo
        | Foo9398.Bar -> None
