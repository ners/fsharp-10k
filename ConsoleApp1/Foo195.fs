namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo195 =
    | Foo of Foo194
    | Bar

[<RequireQualifiedAccess>]
module Foo195 =
    let foo: Foo195 = Foo195.Foo Foo194.foo

    let tryGetFoo (foo: Foo195) : Foo194 option =
        match foo with
        | Foo195.Foo foo -> Some foo
        | Foo195.Bar -> None
