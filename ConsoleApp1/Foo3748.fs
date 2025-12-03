namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3748 = Foo of Foo3747 | Bar

[<RequireQualifiedAccess>]
module Foo3748 =
    let foo: Foo3748 = Foo3748.Foo Foo3747.foo
