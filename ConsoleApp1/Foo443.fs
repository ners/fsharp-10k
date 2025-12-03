namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo443 = Foo of Foo442 | Bar

[<RequireQualifiedAccess>]
module Foo443 =
    let foo: Foo443 = Foo443.Foo Foo442.foo
