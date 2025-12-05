namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4178 =
    | Foo of Foo4177
    | Bar

[<RequireQualifiedAccess>]
module Foo4178 =
    let foo: Foo4178 = Foo4178.Foo Foo4177.foo

    let tryGetFoo (foo: Foo4178) : Foo4177 option =
        match foo with
        | Foo4178.Foo foo -> Some foo
        | Foo4178.Bar -> None
