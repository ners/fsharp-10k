namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4998 =
    | Foo of Foo4997
    | Bar

[<RequireQualifiedAccess>]
module Foo4998 =
    let foo: Foo4998 = Foo4998.Foo Foo4997.foo

    let tryGetFoo (foo: Foo4998) : Foo4997 option =
        match foo with
        | Foo4998.Foo foo -> Some foo
        | Foo4998.Bar -> None
