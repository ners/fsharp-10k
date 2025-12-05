namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4842 =
    | Foo of Foo4841
    | Bar

[<RequireQualifiedAccess>]
module Foo4842 =
    let foo: Foo4842 = Foo4842.Foo Foo4841.foo

    let tryGetFoo (foo: Foo4842) : Foo4841 option =
        match foo with
        | Foo4842.Foo foo -> Some foo
        | Foo4842.Bar -> None
