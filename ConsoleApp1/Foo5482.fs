namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5482 =
    | Foo of Foo5481
    | Bar

[<RequireQualifiedAccess>]
module Foo5482 =
    let foo: Foo5482 = Foo5482.Foo Foo5481.foo

    let tryGetFoo (foo: Foo5482) : Foo5481 option =
        match foo with
        | Foo5482.Foo foo -> Some foo
        | Foo5482.Bar -> None
