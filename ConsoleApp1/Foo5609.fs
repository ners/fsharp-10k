namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5609 =
    | Foo of Foo5608
    | Bar

[<RequireQualifiedAccess>]
module Foo5609 =
    let foo: Foo5609 = Foo5609.Foo Foo5608.foo

    let tryGetFoo (foo: Foo5609) : Foo5608 option =
        match foo with
        | Foo5609.Foo foo -> Some foo
        | Foo5609.Bar -> None
