namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5861 =
    | Foo of Foo5860
    | Bar

[<RequireQualifiedAccess>]
module Foo5861 =
    let foo: Foo5861 = Foo5861.Foo Foo5860.foo

    let tryGetFoo (foo: Foo5861) : Foo5860 option =
        match foo with
        | Foo5861.Foo foo -> Some foo
        | Foo5861.Bar -> None
