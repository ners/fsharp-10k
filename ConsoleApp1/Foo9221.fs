namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9221 =
    | Foo of Foo9220
    | Bar

[<RequireQualifiedAccess>]
module Foo9221 =
    let foo: Foo9221 = Foo9221.Foo Foo9220.foo

    let tryGetFoo (foo: Foo9221) : Foo9220 option =
        match foo with
        | Foo9221.Foo foo -> Some foo
        | Foo9221.Bar -> None
