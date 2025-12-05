namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5199 =
    | Foo of Foo5198
    | Bar

[<RequireQualifiedAccess>]
module Foo5199 =
    let foo: Foo5199 = Foo5199.Foo Foo5198.foo

    let tryGetFoo (foo: Foo5199) : Foo5198 option =
        match foo with
        | Foo5199.Foo foo -> Some foo
        | Foo5199.Bar -> None
