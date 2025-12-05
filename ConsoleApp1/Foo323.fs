namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo323 =
    | Foo of Foo322
    | Bar

[<RequireQualifiedAccess>]
module Foo323 =
    let foo: Foo323 = Foo323.Foo Foo322.foo

    let tryGetFoo (foo: Foo323) : Foo322 option =
        match foo with
        | Foo323.Foo foo -> Some foo
        | Foo323.Bar -> None
