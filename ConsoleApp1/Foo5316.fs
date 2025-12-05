namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5316 =
    | Foo of Foo5315
    | Bar

[<RequireQualifiedAccess>]
module Foo5316 =
    let foo: Foo5316 = Foo5316.Foo Foo5315.foo

    let tryGetFoo (foo: Foo5316) : Foo5315 option =
        match foo with
        | Foo5316.Foo foo -> Some foo
        | Foo5316.Bar -> None
