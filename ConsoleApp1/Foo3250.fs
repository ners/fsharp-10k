namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3250 = Foo of Foo3249 | Bar

[<RequireQualifiedAccess>]
module Foo3250 =
    let foo: Foo3250 = Foo3250.Foo Foo3249.foo
