namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5017 = Foo of Foo5016 | Bar

[<RequireQualifiedAccess>]
module Foo5017 =
    let foo: Foo5017 = Foo5017.Foo Foo5016.foo
