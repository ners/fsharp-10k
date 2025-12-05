namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4398 =
    | Foo of Foo4397
    | Bar

[<RequireQualifiedAccess>]
module Foo4398 =
    let foo: Foo4398 = Foo4398.Foo Foo4397.foo

    let tryGetFoo (foo: Foo4398) : Foo4397 option =
        match foo with
        | Foo4398.Foo foo -> Some foo
        | Foo4398.Bar -> None
