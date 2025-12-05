namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo239 =
    | Foo of Foo238
    | Bar

[<RequireQualifiedAccess>]
module Foo239 =
    let foo: Foo239 = Foo239.Foo Foo238.foo

    let tryGetFoo (foo: Foo239) : Foo238 option =
        match foo with
        | Foo239.Foo foo -> Some foo
        | Foo239.Bar -> None
