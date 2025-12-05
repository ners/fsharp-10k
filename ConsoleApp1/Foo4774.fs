namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4774 =
    | Foo of Foo4773
    | Bar

[<RequireQualifiedAccess>]
module Foo4774 =
    let foo: Foo4774 = Foo4774.Foo Foo4773.foo

    let tryGetFoo (foo: Foo4774) : Foo4773 option =
        match foo with
        | Foo4774.Foo foo -> Some foo
        | Foo4774.Bar -> None
