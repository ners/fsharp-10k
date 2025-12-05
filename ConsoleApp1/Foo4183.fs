namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4183 =
    | Foo of Foo4182
    | Bar

[<RequireQualifiedAccess>]
module Foo4183 =
    let foo: Foo4183 = Foo4183.Foo Foo4182.foo

    let tryGetFoo (foo: Foo4183) : Foo4182 option =
        match foo with
        | Foo4183.Foo foo -> Some foo
        | Foo4183.Bar -> None
