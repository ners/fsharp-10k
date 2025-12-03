namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo845 = Foo of Foo844 | Bar

[<RequireQualifiedAccess>]
module Foo845 =
    let foo: Foo845 = Foo845.Foo Foo844.foo
