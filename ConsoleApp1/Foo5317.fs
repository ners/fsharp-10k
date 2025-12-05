namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5317 =
    | Foo of Foo5316
    | Bar

[<RequireQualifiedAccess>]
module Foo5317 =
    let foo: Foo5317 = Foo5317.Foo Foo5316.foo

    let tryGetFoo (foo: Foo5317) : Foo5316 option =
        match foo with
        | Foo5317.Foo foo -> Some foo
        | Foo5317.Bar -> None
