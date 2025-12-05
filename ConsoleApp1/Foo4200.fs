namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4200 =
    | Foo of Foo4199
    | Bar

[<RequireQualifiedAccess>]
module Foo4200 =
    let foo: Foo4200 = Foo4200.Foo Foo4199.foo

    let tryGetFoo (foo: Foo4200) : Foo4199 option =
        match foo with
        | Foo4200.Foo foo -> Some foo
        | Foo4200.Bar -> None
