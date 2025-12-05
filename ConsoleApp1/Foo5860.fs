namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5860 =
    | Foo of Foo5859
    | Bar

[<RequireQualifiedAccess>]
module Foo5860 =
    let foo: Foo5860 = Foo5860.Foo Foo5859.foo

    let tryGetFoo (foo: Foo5860) : Foo5859 option =
        match foo with
        | Foo5860.Foo foo -> Some foo
        | Foo5860.Bar -> None
