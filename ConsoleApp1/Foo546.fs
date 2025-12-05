namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo546 =
    | Foo of Foo545
    | Bar

[<RequireQualifiedAccess>]
module Foo546 =
    let foo: Foo546 = Foo546.Foo Foo545.foo

    let tryGetFoo (foo: Foo546) : Foo545 option =
        match foo with
        | Foo546.Foo foo -> Some foo
        | Foo546.Bar -> None
