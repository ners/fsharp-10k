namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5283 =
    | Foo of Foo5282
    | Bar

[<RequireQualifiedAccess>]
module Foo5283 =
    let foo: Foo5283 = Foo5283.Foo Foo5282.foo

    let tryGetFoo (foo: Foo5283) : Foo5282 option =
        match foo with
        | Foo5283.Foo foo -> Some foo
        | Foo5283.Bar -> None
