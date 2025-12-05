namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo104 =
    | Foo of Foo103
    | Bar

[<RequireQualifiedAccess>]
module Foo104 =
    let foo: Foo104 = Foo104.Foo Foo103.foo

    let tryGetFoo (foo: Foo104) : Foo103 option =
        match foo with
        | Foo104.Foo foo -> Some foo
        | Foo104.Bar -> None
