namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8195 =
    | Foo of Foo8194
    | Bar

[<RequireQualifiedAccess>]
module Foo8195 =
    let foo: Foo8195 = Foo8195.Foo Foo8194.foo

    let tryGetFoo (foo: Foo8195) : Foo8194 option =
        match foo with
        | Foo8195.Foo foo -> Some foo
        | Foo8195.Bar -> None
