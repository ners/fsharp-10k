namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4468 =
    | Foo of Foo4467
    | Bar

[<RequireQualifiedAccess>]
module Foo4468 =
    let foo: Foo4468 = Foo4468.Foo Foo4467.foo

    let tryGetFoo (foo: Foo4468) : Foo4467 option =
        match foo with
        | Foo4468.Foo foo -> Some foo
        | Foo4468.Bar -> None
