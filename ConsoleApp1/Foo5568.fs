namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5568 =
    | Foo of Foo5567
    | Bar

[<RequireQualifiedAccess>]
module Foo5568 =
    let foo: Foo5568 = Foo5568.Foo Foo5567.foo

    let tryGetFoo (foo: Foo5568) : Foo5567 option =
        match foo with
        | Foo5568.Foo foo -> Some foo
        | Foo5568.Bar -> None
