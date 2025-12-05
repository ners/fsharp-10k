namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4929 =
    | Foo of Foo4928
    | Bar

[<RequireQualifiedAccess>]
module Foo4929 =
    let foo: Foo4929 = Foo4929.Foo Foo4928.foo

    let tryGetFoo (foo: Foo4929) : Foo4928 option =
        match foo with
        | Foo4929.Foo foo -> Some foo
        | Foo4929.Bar -> None
