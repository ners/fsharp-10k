namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4326 =
    | Foo of Foo4325
    | Bar

[<RequireQualifiedAccess>]
module Foo4326 =
    let foo: Foo4326 = Foo4326.Foo Foo4325.foo

    let tryGetFoo (foo: Foo4326) : Foo4325 option =
        match foo with
        | Foo4326.Foo foo -> Some foo
        | Foo4326.Bar -> None
