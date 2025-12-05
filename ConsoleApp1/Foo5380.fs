namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5380 =
    | Foo of Foo5379
    | Bar

[<RequireQualifiedAccess>]
module Foo5380 =
    let foo: Foo5380 = Foo5380.Foo Foo5379.foo

    let tryGetFoo (foo: Foo5380) : Foo5379 option =
        match foo with
        | Foo5380.Foo foo -> Some foo
        | Foo5380.Bar -> None
