namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5546 =
    | Foo of Foo5545
    | Bar

[<RequireQualifiedAccess>]
module Foo5546 =
    let foo: Foo5546 = Foo5546.Foo Foo5545.foo

    let tryGetFoo (foo: Foo5546) : Foo5545 option =
        match foo with
        | Foo5546.Foo foo -> Some foo
        | Foo5546.Bar -> None
