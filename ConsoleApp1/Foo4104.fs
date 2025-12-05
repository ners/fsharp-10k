namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4104 =
    | Foo of Foo4103
    | Bar

[<RequireQualifiedAccess>]
module Foo4104 =
    let foo: Foo4104 = Foo4104.Foo Foo4103.foo

    let tryGetFoo (foo: Foo4104) : Foo4103 option =
        match foo with
        | Foo4104.Foo foo -> Some foo
        | Foo4104.Bar -> None
