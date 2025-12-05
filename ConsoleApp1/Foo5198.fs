namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5198 =
    | Foo of Foo5197
    | Bar

[<RequireQualifiedAccess>]
module Foo5198 =
    let foo: Foo5198 = Foo5198.Foo Foo5197.foo

    let tryGetFoo (foo: Foo5198) : Foo5197 option =
        match foo with
        | Foo5198.Foo foo -> Some foo
        | Foo5198.Bar -> None
