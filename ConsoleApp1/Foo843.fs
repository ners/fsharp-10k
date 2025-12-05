namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo843 =
    | Foo of Foo842
    | Bar

[<RequireQualifiedAccess>]
module Foo843 =
    let foo: Foo843 = Foo843.Foo Foo842.foo

    let tryGetFoo (foo: Foo843) : Foo842 option =
        match foo with
        | Foo843.Foo foo -> Some foo
        | Foo843.Bar -> None
