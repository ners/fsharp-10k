namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4808 =
    | Foo of Foo4807
    | Bar

[<RequireQualifiedAccess>]
module Foo4808 =
    let foo: Foo4808 = Foo4808.Foo Foo4807.foo

    let tryGetFoo (foo: Foo4808) : Foo4807 option =
        match foo with
        | Foo4808.Foo foo -> Some foo
        | Foo4808.Bar -> None
