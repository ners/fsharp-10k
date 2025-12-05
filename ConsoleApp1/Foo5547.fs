namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5547 =
    | Foo of Foo5546
    | Bar

[<RequireQualifiedAccess>]
module Foo5547 =
    let foo: Foo5547 = Foo5547.Foo Foo5546.foo

    let tryGetFoo (foo: Foo5547) : Foo5546 option =
        match foo with
        | Foo5547.Foo foo -> Some foo
        | Foo5547.Bar -> None
