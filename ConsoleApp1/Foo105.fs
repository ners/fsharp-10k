namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo105 = Foo of Foo104 | Bar

[<RequireQualifiedAccess>]
module Foo105 =
    let foo: Foo105 = Foo105.Foo Foo104.foo
