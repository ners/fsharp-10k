namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4331 =
    | Foo of Foo4330
    | Bar

[<RequireQualifiedAccess>]
module Foo4331 =
    let foo: Foo4331 = Foo4331.Foo Foo4330.foo

    let tryGetFoo (foo: Foo4331) : Foo4330 option =
        match foo with
        | Foo4331.Foo foo -> Some foo
        | Foo4331.Bar -> None
