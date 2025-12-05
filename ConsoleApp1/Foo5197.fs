namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5197 =
    | Foo of Foo5196
    | Bar

[<RequireQualifiedAccess>]
module Foo5197 =
    let foo: Foo5197 = Foo5197.Foo Foo5196.foo

    let tryGetFoo (foo: Foo5197) : Foo5196 option =
        match foo with
        | Foo5197.Foo foo -> Some foo
        | Foo5197.Bar -> None
