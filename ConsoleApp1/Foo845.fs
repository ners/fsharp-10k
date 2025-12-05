namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo845 =
    | Foo of Foo844
    | Bar

[<RequireQualifiedAccess>]
module Foo845 =
    let foo: Foo845 = Foo845.Foo Foo844.foo

    let tryGetFoo (foo: Foo845) : Foo844 option =
        match foo with
        | Foo845.Foo foo -> Some foo
        | Foo845.Bar -> None
