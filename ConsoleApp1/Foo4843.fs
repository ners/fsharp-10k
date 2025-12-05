namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4843 =
    | Foo of Foo4842
    | Bar

[<RequireQualifiedAccess>]
module Foo4843 =
    let foo: Foo4843 = Foo4843.Foo Foo4842.foo

    let tryGetFoo (foo: Foo4843) : Foo4842 option =
        match foo with
        | Foo4843.Foo foo -> Some foo
        | Foo4843.Bar -> None
