namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9666 =
    | Foo of Foo9665
    | Bar

[<RequireQualifiedAccess>]
module Foo9666 =
    let foo: Foo9666 = Foo9666.Foo Foo9665.foo

    let tryGetFoo (foo: Foo9666) : Foo9665 option =
        match foo with
        | Foo9666.Foo foo -> Some foo
        | Foo9666.Bar -> None
