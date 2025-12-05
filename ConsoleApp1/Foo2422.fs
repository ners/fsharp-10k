namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2422 =
    | Foo of Foo2421
    | Bar

[<RequireQualifiedAccess>]
module Foo2422 =
    let foo: Foo2422 = Foo2422.Foo Foo2421.foo

    let tryGetFoo (foo: Foo2422) : Foo2421 option =
        match foo with
        | Foo2422.Foo foo -> Some foo
        | Foo2422.Bar -> None
