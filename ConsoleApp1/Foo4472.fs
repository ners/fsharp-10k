namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4472 =
    | Foo of Foo4471
    | Bar

[<RequireQualifiedAccess>]
module Foo4472 =
    let foo: Foo4472 = Foo4472.Foo Foo4471.foo

    let tryGetFoo (foo: Foo4472) : Foo4471 option =
        match foo with
        | Foo4472.Foo foo -> Some foo
        | Foo4472.Bar -> None
