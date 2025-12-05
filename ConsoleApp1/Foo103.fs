namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo103 =
    | Foo of Foo102
    | Bar

[<RequireQualifiedAccess>]
module Foo103 =
    let foo: Foo103 = Foo103.Foo Foo102.foo

    let tryGetFoo (foo: Foo103) : Foo102 option =
        match foo with
        | Foo103.Foo foo -> Some foo
        | Foo103.Bar -> None
