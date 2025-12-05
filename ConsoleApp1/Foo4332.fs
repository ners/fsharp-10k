namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4332 =
    | Foo of Foo4331
    | Bar

[<RequireQualifiedAccess>]
module Foo4332 =
    let foo: Foo4332 = Foo4332.Foo Foo4331.foo

    let tryGetFoo (foo: Foo4332) : Foo4331 option =
        match foo with
        | Foo4332.Foo foo -> Some foo
        | Foo4332.Bar -> None
