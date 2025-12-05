namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo844 =
    | Foo of Foo843
    | Bar

[<RequireQualifiedAccess>]
module Foo844 =
    let foo: Foo844 = Foo844.Foo Foo843.foo

    let tryGetFoo (foo: Foo844) : Foo843 option =
        match foo with
        | Foo844.Foo foo -> Some foo
        | Foo844.Bar -> None
