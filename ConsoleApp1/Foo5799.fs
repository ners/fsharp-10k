namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5799 =
    | Foo of Foo5798
    | Bar

[<RequireQualifiedAccess>]
module Foo5799 =
    let foo: Foo5799 = Foo5799.Foo Foo5798.foo

    let tryGetFoo (foo: Foo5799) : Foo5798 option =
        match foo with
        | Foo5799.Foo foo -> Some foo
        | Foo5799.Bar -> None
