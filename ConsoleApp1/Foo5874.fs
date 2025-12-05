namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5874 =
    | Foo of Foo5873
    | Bar

[<RequireQualifiedAccess>]
module Foo5874 =
    let foo: Foo5874 = Foo5874.Foo Foo5873.foo

    let tryGetFoo (foo: Foo5874) : Foo5873 option =
        match foo with
        | Foo5874.Foo foo -> Some foo
        | Foo5874.Bar -> None
