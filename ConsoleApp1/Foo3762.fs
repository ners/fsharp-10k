namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3762 = Foo of Foo3761 | Bar

[<RequireQualifiedAccess>]
module Foo3762 =
    let foo: Foo3762 = Foo3762.Foo Foo3761.foo
