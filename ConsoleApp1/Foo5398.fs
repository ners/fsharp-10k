namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5398 =
    | Foo of Foo5397
    | Bar

[<RequireQualifiedAccess>]
module Foo5398 =
    let foo: Foo5398 = Foo5398.Foo Foo5397.foo

    let tryGetFoo (foo: Foo5398) : Foo5397 option =
        match foo with
        | Foo5398.Foo foo -> Some foo
        | Foo5398.Bar -> None
